namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9866 = Foo of Foo9865 | Bar

[<RequireQualifiedAccess>]
module Foo9866 =
    let foo: Foo9866 = Foo9866.Foo Foo9865.foo
