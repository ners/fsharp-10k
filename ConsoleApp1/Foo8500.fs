namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8500 =
    | Foo of Foo8499
    | Bar

[<RequireQualifiedAccess>]
module Foo8500 =
    let foo: Foo8500 = Foo8500.Foo Foo8499.foo

    let tryGetFoo (foo: Foo8500) : Foo8499 option =
        match foo with
        | Foo8500.Foo foo -> Some foo
        | Foo8500.Bar -> None
