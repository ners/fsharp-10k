namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6804 = Foo of Foo6803 | Bar

[<RequireQualifiedAccess>]
module Foo6804 =
    let foo: Foo6804 = Foo6804.Foo Foo6803.foo
