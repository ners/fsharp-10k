namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6332 =
    | Foo of Foo6331
    | Bar

[<RequireQualifiedAccess>]
module Foo6332 =
    let foo: Foo6332 = Foo6332.Foo Foo6331.foo

    let tryGetFoo (foo: Foo6332) : Foo6331 option =
        match foo with
        | Foo6332.Foo foo -> Some foo
        | Foo6332.Bar -> None
