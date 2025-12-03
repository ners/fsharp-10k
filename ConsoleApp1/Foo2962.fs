namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2962 = Foo of Foo2961 | Bar

[<RequireQualifiedAccess>]
module Foo2962 =
    let foo: Foo2962 = Foo2962.Foo Foo2961.foo
