namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6805 = Foo of Foo6804 | Bar

[<RequireQualifiedAccess>]
module Foo6805 =
    let foo: Foo6805 = Foo6805.Foo Foo6804.foo
