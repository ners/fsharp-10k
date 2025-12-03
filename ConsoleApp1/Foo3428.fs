namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3428 = Foo of Foo3427 | Bar

[<RequireQualifiedAccess>]
module Foo3428 =
    let foo: Foo3428 = Foo3428.Foo Foo3427.foo
