namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6315 =
    | Foo of Foo6314
    | Bar

[<RequireQualifiedAccess>]
module Foo6315 =
    let foo: Foo6315 = Foo6315.Foo Foo6314.foo

    let tryGetFoo (foo: Foo6315) : Foo6314 option =
        match foo with
        | Foo6315.Foo foo -> Some foo
        | Foo6315.Bar -> None
