namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9079 = Foo of Foo9078 | Bar

[<RequireQualifiedAccess>]
module Foo9079 =
    let foo: Foo9079 = Foo9079.Foo Foo9078.foo
