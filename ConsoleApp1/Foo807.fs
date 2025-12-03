namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo807 = Foo of Foo806 | Bar

[<RequireQualifiedAccess>]
module Foo807 =
    let foo: Foo807 = Foo807.Foo Foo806.foo
