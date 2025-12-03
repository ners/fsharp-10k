namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8297 = Foo of Foo8296 | Bar

[<RequireQualifiedAccess>]
module Foo8297 =
    let foo: Foo8297 = Foo8297.Foo Foo8296.foo
