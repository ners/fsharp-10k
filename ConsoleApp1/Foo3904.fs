namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3904 =
    | Foo of Foo3903
    | Bar

[<RequireQualifiedAccess>]
module Foo3904 =
    let foo: Foo3904 = Foo3904.Foo Foo3903.foo

    let tryGetFoo (foo: Foo3904) : Foo3903 option =
        match foo with
        | Foo3904.Foo foo -> Some foo
        | Foo3904.Bar -> None
