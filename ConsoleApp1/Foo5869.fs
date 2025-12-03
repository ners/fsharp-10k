namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5869 = Foo of Foo5868 | Bar

[<RequireQualifiedAccess>]
module Foo5869 =
    let foo: Foo5869 = Foo5869.Foo Foo5868.foo
