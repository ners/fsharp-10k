namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1334 =
    | Foo of Foo1333
    | Bar

[<RequireQualifiedAccess>]
module Foo1334 =
    let foo: Foo1334 = Foo1334.Foo Foo1333.foo

    let tryGetFoo (foo: Foo1334) : Foo1333 option =
        match foo with
        | Foo1334.Foo foo -> Some foo
        | Foo1334.Bar -> None
