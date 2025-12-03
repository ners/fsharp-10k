namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6590 = Foo of Foo6589 | Bar

[<RequireQualifiedAccess>]
module Foo6590 =
    let foo: Foo6590 = Foo6590.Foo Foo6589.foo
