namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8199 =
    | Foo of Foo8198
    | Bar

[<RequireQualifiedAccess>]
module Foo8199 =
    let foo: Foo8199 = Foo8199.Foo Foo8198.foo

    let tryGetFoo (foo: Foo8199) : Foo8198 option =
        match foo with
        | Foo8199.Foo foo -> Some foo
        | Foo8199.Bar -> None
