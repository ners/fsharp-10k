namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1913 = Foo of Foo1912 | Bar

[<RequireQualifiedAccess>]
module Foo1913 =
    let foo: Foo1913 = Foo1913.Foo Foo1912.foo
