namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8723 = Foo of Foo8722 | Bar

[<RequireQualifiedAccess>]
module Foo8723 =
    let foo: Foo8723 = Foo8723.Foo Foo8722.foo
