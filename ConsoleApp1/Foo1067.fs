namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1067 = Foo of Foo1066 | Bar

[<RequireQualifiedAccess>]
module Foo1067 =
    let foo: Foo1067 = Foo1067.Foo Foo1066.foo
