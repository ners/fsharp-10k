namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8477 = Foo of Foo8476 | Bar

[<RequireQualifiedAccess>]
module Foo8477 =
    let foo: Foo8477 = Foo8477.Foo Foo8476.foo
