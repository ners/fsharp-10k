namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6634 =
    | Foo of Foo6633
    | Bar

[<RequireQualifiedAccess>]
module Foo6634 =
    let foo: Foo6634 = Foo6634.Foo Foo6633.foo

    let tryGetFoo (foo: Foo6634) : Foo6633 option =
        match foo with
        | Foo6634.Foo foo -> Some foo
        | Foo6634.Bar -> None
