namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3687 = Foo of Foo3686 | Bar

[<RequireQualifiedAccess>]
module Foo3687 =
    let foo: Foo3687 = Foo3687.Foo Foo3686.foo
