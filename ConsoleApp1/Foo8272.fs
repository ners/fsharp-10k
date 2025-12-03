namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8272 = Foo of Foo8271 | Bar

[<RequireQualifiedAccess>]
module Foo8272 =
    let foo: Foo8272 = Foo8272.Foo Foo8271.foo
