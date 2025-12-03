namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8724 = Foo of Foo8723 | Bar

[<RequireQualifiedAccess>]
module Foo8724 =
    let foo: Foo8724 = Foo8724.Foo Foo8723.foo
