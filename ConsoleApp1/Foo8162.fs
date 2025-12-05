namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8162 =
    | Foo of Foo8161
    | Bar

[<RequireQualifiedAccess>]
module Foo8162 =
    let foo: Foo8162 = Foo8162.Foo Foo8161.foo

    let tryGetFoo (foo: Foo8162) : Foo8161 option =
        match foo with
        | Foo8162.Foo foo -> Some foo
        | Foo8162.Bar -> None
