namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8946 = Foo of Foo8945 | Bar

[<RequireQualifiedAccess>]
module Foo8946 =
    let foo: Foo8946 = Foo8946.Foo Foo8945.foo
