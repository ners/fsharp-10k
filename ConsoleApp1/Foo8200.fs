namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8200 =
    | Foo of Foo8199
    | Bar

[<RequireQualifiedAccess>]
module Foo8200 =
    let foo: Foo8200 = Foo8200.Foo Foo8199.foo

    let tryGetFoo (foo: Foo8200) : Foo8199 option =
        match foo with
        | Foo8200.Foo foo -> Some foo
        | Foo8200.Bar -> None
