namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6673 = Foo of Foo6672 | Bar

[<RequireQualifiedAccess>]
module Foo6673 =
    let foo: Foo6673 = Foo6673.Foo Foo6672.foo
