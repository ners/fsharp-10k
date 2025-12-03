namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6525 = Foo of Foo6524 | Bar

[<RequireQualifiedAccess>]
module Foo6525 =
    let foo: Foo6525 = Foo6525.Foo Foo6524.foo
