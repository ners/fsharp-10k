namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8177 = Foo of Foo8176 | Bar

[<RequireQualifiedAccess>]
module Foo8177 =
    let foo: Foo8177 = Foo8177.Foo Foo8176.foo
