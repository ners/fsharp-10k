namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2403 =
    | Foo of Foo2402
    | Bar

[<RequireQualifiedAccess>]
module Foo2403 =
    let foo: Foo2403 = Foo2403.Foo Foo2402.foo

    let tryGetFoo (foo: Foo2403) : Foo2402 option =
        match foo with
        | Foo2403.Foo foo -> Some foo
        | Foo2403.Bar -> None
