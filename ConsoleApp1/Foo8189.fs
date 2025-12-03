namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8189 = Foo of Foo8188 | Bar

[<RequireQualifiedAccess>]
module Foo8189 =
    let foo: Foo8189 = Foo8189.Foo Foo8188.foo
