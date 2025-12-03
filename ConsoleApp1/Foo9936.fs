namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9936 = Foo of Foo9935 | Bar

[<RequireQualifiedAccess>]
module Foo9936 =
    let foo: Foo9936 = Foo9936.Foo Foo9935.foo
