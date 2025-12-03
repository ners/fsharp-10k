namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5773 = Foo of Foo5772 | Bar

[<RequireQualifiedAccess>]
module Foo5773 =
    let foo: Foo5773 = Foo5773.Foo Foo5772.foo
