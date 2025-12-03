namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1962 = Foo of Foo1961 | Bar

[<RequireQualifiedAccess>]
module Foo1962 =
    let foo: Foo1962 = Foo1962.Foo Foo1961.foo
