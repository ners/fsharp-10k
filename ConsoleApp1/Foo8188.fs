namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8188 = Foo of Foo8187 | Bar

[<RequireQualifiedAccess>]
module Foo8188 =
    let foo: Foo8188 = Foo8188.Foo Foo8187.foo
