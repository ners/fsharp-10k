namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8308 = Foo of Foo8307 | Bar

[<RequireQualifiedAccess>]
module Foo8308 =
    let foo: Foo8308 = Foo8308.Foo Foo8307.foo
