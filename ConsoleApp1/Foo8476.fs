namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8476 = Foo of Foo8475 | Bar

[<RequireQualifiedAccess>]
module Foo8476 =
    let foo: Foo8476 = Foo8476.Foo Foo8475.foo
