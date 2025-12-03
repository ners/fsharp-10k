namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2875 = Foo of Foo2874 | Bar

[<RequireQualifiedAccess>]
module Foo2875 =
    let foo: Foo2875 = Foo2875.Foo Foo2874.foo
