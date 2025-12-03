namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6723 = Foo of Foo6722 | Bar

[<RequireQualifiedAccess>]
module Foo6723 =
    let foo: Foo6723 = Foo6723.Foo Foo6722.foo
