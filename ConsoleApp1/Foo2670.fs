namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2670 =
    | Foo of Foo2669
    | Bar

[<RequireQualifiedAccess>]
module Foo2670 =
    let foo: Foo2670 = Foo2670.Foo Foo2669.foo

    let tryGetFoo (foo: Foo2670) : Foo2669 option =
        match foo with
        | Foo2670.Foo foo -> Some foo
        | Foo2670.Bar -> None
