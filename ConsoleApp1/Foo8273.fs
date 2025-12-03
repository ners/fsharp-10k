namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8273 = Foo of Foo8272 | Bar

[<RequireQualifiedAccess>]
module Foo8273 =
    let foo: Foo8273 = Foo8273.Foo Foo8272.foo
