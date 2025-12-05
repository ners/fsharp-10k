namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2872 =
    | Foo of Foo2871
    | Bar

[<RequireQualifiedAccess>]
module Foo2872 =
    let foo: Foo2872 = Foo2872.Foo Foo2871.foo

    let tryGetFoo (foo: Foo2872) : Foo2871 option =
        match foo with
        | Foo2872.Foo foo -> Some foo
        | Foo2872.Bar -> None
