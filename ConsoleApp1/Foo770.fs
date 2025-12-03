namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo770 = Foo of Foo769 | Bar

[<RequireQualifiedAccess>]
module Foo770 =
    let foo: Foo770 = Foo770.Foo Foo769.foo
