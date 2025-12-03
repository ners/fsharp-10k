namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6103 = Foo of Foo6102 | Bar

[<RequireQualifiedAccess>]
module Foo6103 =
    let foo: Foo6103 = Foo6103.Foo Foo6102.foo
