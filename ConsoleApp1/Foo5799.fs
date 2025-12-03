namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5799 = Foo of Foo5798 | Bar

[<RequireQualifiedAccess>]
module Foo5799 =
    let foo: Foo5799 = Foo5799.Foo Foo5798.foo
