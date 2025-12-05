namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1335 =
    | Foo of Foo1334
    | Bar

[<RequireQualifiedAccess>]
module Foo1335 =
    let foo: Foo1335 = Foo1335.Foo Foo1334.foo

    let tryGetFoo (foo: Foo1335) : Foo1334 option =
        match foo with
        | Foo1335.Foo foo -> Some foo
        | Foo1335.Bar -> None
