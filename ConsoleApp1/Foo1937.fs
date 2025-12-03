namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1937 = Foo of Foo1936 | Bar

[<RequireQualifiedAccess>]
module Foo1937 =
    let foo: Foo1937 = Foo1937.Foo Foo1936.foo
