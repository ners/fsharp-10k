namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9188 = Foo of Foo9187 | Bar

[<RequireQualifiedAccess>]
module Foo9188 =
    let foo: Foo9188 = Foo9188.Foo Foo9187.foo
