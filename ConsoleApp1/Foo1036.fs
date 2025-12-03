namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1036 = Foo of Foo1035 | Bar

[<RequireQualifiedAccess>]
module Foo1036 =
    let foo: Foo1036 = Foo1036.Foo Foo1035.foo
