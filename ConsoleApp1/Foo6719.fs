namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6719 = Foo of Foo6718 | Bar

[<RequireQualifiedAccess>]
module Foo6719 =
    let foo: Foo6719 = Foo6719.Foo Foo6718.foo
