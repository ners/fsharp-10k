namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1334 = Foo of Foo1333 | Bar

[<RequireQualifiedAccess>]
module Foo1334 =
    let foo: Foo1334 = Foo1334.Foo Foo1333.foo
