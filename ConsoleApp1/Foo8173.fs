namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8173 = Foo of Foo8172 | Bar

[<RequireQualifiedAccess>]
module Foo8173 =
    let foo: Foo8173 = Foo8173.Foo Foo8172.foo
