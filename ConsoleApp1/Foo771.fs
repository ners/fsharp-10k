namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo771 = Foo of Foo770 | Bar

[<RequireQualifiedAccess>]
module Foo771 =
    let foo: Foo771 = Foo771.Foo Foo770.foo
