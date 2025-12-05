namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6331 =
    | Foo of Foo6330
    | Bar

[<RequireQualifiedAccess>]
module Foo6331 =
    let foo: Foo6331 = Foo6331.Foo Foo6330.foo

    let tryGetFoo (foo: Foo6331) : Foo6330 option =
        match foo with
        | Foo6331.Foo foo -> Some foo
        | Foo6331.Bar -> None
