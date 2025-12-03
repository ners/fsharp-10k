namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5912 = Foo of Foo5911 | Bar

[<RequireQualifiedAccess>]
module Foo5912 =
    let foo: Foo5912 = Foo5912.Foo Foo5911.foo
