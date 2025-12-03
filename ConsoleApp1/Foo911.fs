namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo911 = Foo of Foo910 | Bar

[<RequireQualifiedAccess>]
module Foo911 =
    let foo: Foo911 = Foo911.Foo Foo910.foo
