namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo423 = Foo of Foo422 | Bar

[<RequireQualifiedAccess>]
module Foo423 =
    let foo: Foo423 = Foo423.Foo Foo422.foo
