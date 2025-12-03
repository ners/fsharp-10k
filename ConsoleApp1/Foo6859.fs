namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6859 = Foo of Foo6858 | Bar

[<RequireQualifiedAccess>]
module Foo6859 =
    let foo: Foo6859 = Foo6859.Foo Foo6858.foo
