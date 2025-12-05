namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8904 =
    | Foo of Foo8903
    | Bar

[<RequireQualifiedAccess>]
module Foo8904 =
    let foo: Foo8904 = Foo8904.Foo Foo8903.foo

    let tryGetFoo (foo: Foo8904) : Foo8903 option =
        match foo with
        | Foo8904.Foo foo -> Some foo
        | Foo8904.Bar -> None
