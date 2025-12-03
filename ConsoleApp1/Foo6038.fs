namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6038 = Foo of Foo6037 | Bar

[<RequireQualifiedAccess>]
module Foo6038 =
    let foo: Foo6038 = Foo6038.Foo Foo6037.foo
