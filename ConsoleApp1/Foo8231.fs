namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8231 = Foo of Foo8230 | Bar

[<RequireQualifiedAccess>]
module Foo8231 =
    let foo: Foo8231 = Foo8231.Foo Foo8230.foo
