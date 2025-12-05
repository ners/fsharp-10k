namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6733 =
    | Foo of Foo6732
    | Bar

[<RequireQualifiedAccess>]
module Foo6733 =
    let foo: Foo6733 = Foo6733.Foo Foo6732.foo

    let tryGetFoo (foo: Foo6733) : Foo6732 option =
        match foo with
        | Foo6733.Foo foo -> Some foo
        | Foo6733.Bar -> None
